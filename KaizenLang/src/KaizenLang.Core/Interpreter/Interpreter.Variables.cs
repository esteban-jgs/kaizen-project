namespace KaizenLang.Core;

public partial class Interpreter
{
    private object? ExecuteVariableDeclaration(Node node)
    {
        if (node.Children.Count >= 2)
        {
            var typeNode = node.Children[0];
            var nameNode = node.Children[1];

            // Support both parser shapes:
            // - typeNode.Type == "string" (no children)
            // - typeNode.Children[0].Type == "string"
            var (declaredType, primitiveType) = ExtractTypeInfo(typeNode);
            if (string.IsNullOrEmpty(declaredType))
                declaredType = typeNode.Type;
            if (string.IsNullOrEmpty(primitiveType))
                primitiveType = typeNode.Type;

            string name = string.Empty;
            if (nameNode.Children.Count > 0)
                name = nameNode.Children[0].Type;
            else
                name = nameNode.Type;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(declaredType))
                return null;

            if (!currentScope.DeclareVariable(name, declaredType, 0))
            {
                throw new Exception($"Variable '{name}' ya está declarada");
            }

            // Si tiene inicialización
            if (node.Children.Count > 2)
            {
                var valueNode = node.Children[2];
                var rawValue = ExecuteNode(valueNode.Children[0]);
                object? finalValue = rawValue;
                // If initialization came from input (string token) and we know the declared type, try to convert
                if (rawValue is string rawStr)
                {
                    finalValue = ConvertTokenToType(rawStr, primitiveType);
                }
                finalValue = CoerceValueToDeclaredType(finalValue, declaredType);
                currentScope.SetVariableValue(name, finalValue);
                if (VerboseMode)
                    output.Add($"Variable '{name}' declarada e inicializada con valor: {finalValue?.ToString() ?? "null"}");
            }
            else
            {
                if (VerboseMode)
                    output.Add($"Variable '{name}' de tipo '{declaredType}' declarada");
            }
        }
        return null;
    }

    private object? ExecuteAssignment(Node node)
    {
        if (node.Children.Count >= 2)
        {
            var varNode = node.Children[0];
            var valueNode = node.Children[1];
            // Assignment to index access: e.g. a[0] = expr
            if (varNode.Type == "IndexAccess")
            {
                // Evaluate target (should return IList)
                var targetNode = varNode.Children[0];
                var indexNode = varNode.Children[1];
                var target = ExecuteNode(targetNode);
                var idxVal = ExecuteNode(indexNode);
                var rawValue = ExecuteNode(valueNode);

                if (target is System.Collections.IList listTarget && idxVal is int i)
                {
                    if (i < 0 || i >= listTarget.Count)
                        throw new Exception($"Index fuera de rango: {i}");
                    listTarget[i] = rawValue is System.Collections.IList
                        ? rawValue
                        : CoerceValueToDeclaredType(rawValue, ElementTypeOf(targetNode));
                    if (VerboseMode)
                        output.Add($"Index '{i}' asignado con valor: {rawValue}");
                    return null;
                }
                else
                {
                    throw new Exception($"No se puede asignar por índice: el destino es {DescribeType(target)} y el índice es {DescribeType(idxVal)}");
                }
            }

            if (varNode.Children.Count > 0)
            {
                var varName = varNode.Children[0].Type;
                var rawValue = ExecuteNode(valueNode);
                object? finalValue = rawValue;
                // Try to find the declared type of variable
                var symbol = currentScope.LookupVariable(varName);
                var symbolType = symbol?.Type ?? string.Empty;
                var primitiveSymbolType = ExtractPrimitiveType(symbolType);
                if (rawValue is string rawStr && symbol != null)
                {
                    finalValue = ConvertTokenToType(rawStr, primitiveSymbolType);
                }
                finalValue = CoerceValueToDeclaredType(finalValue, symbolType);
                if (!currentScope.SetVariableValue(varName, finalValue))
                {
                    throw new Exception($"Variable '{varName}' no está declarada");
                }

                if (VerboseMode)
                    output.Add($"Variable '{varName}' asignada con valor: {finalValue?.ToString() ?? "null"}");
            }
        }
        return null;
    }

    // Tipo declarado de los elementos de la colección que se indexa: bankai en a[0] o m[0][1] si la
    // variable es chainsaw<bankai> o hogyoku<bankai>.
    private string ElementTypeOf(Node target)
    {
        while (target.Type == "IndexAccess" && target.Children.Count > 0)
            target = target.Children[0];

        var name = target.Children.Count > 0 ? target.Children[0].Type : string.Empty;
        return ExtractPrimitiveType(currentScope.LookupVariable(name)?.Type ?? string.Empty);
    }
}
