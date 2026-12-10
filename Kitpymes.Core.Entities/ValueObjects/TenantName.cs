// -----------------------------------------------------------------------
// <copyright file="TenantName.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Entities.ValueObjects;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Kitpymes.Core.Entities.Internal;

/// <summary>
/// Objeto de valor para nombres de tenants.
/// </summary>
public sealed class TenantName : ValueObjectBase, IStoredValueObject<TenantName, string>
{
    private TenantName() { }

    private TenantName(string? tenantName) => Value = Validate(tenantName);

    /// <summary>
    /// Obtiene un nombre vacio.
    /// </summary>
    public static TenantName Null => new ();

    /// <summary>
    /// Obtiene un valor que indica si el nombre esta vacio.
    /// </summary>
    public bool IsNull => Value.ToIsNullOrEmpty();

    /// <summary>
    /// Obtiene el nombre.
    /// </summary>
    public string? Value { get; private set; }

    /// <summary>
    /// Crea un nuevo nombre.
    /// </summary>
    /// <param name="tenantName">Nombre nuevo.</param>
    /// <returns>Name | ArgumentException.</returns>
    [return: NotNull]
    public static TenantName Create(string? tenantName) => new (tenantName);

    /// <summary>
    /// Reconstruye el valor guardado tal cual, sin validar (ver <see cref="IStoredValueObject{TSelf, TValue}"/>).
    /// </summary>
    /// <param name="value">El valor leído de la base.</param>
    /// <returns>TenantName.</returns>
    static TenantName IStoredValueObject<TenantName, string>.FromStored(string? value) => new () { Value = value };

    /// <summary>
    /// Devuelve el nombre.
    /// </summary>
    /// <returns>string.</returns>
    public override string ToString() => $"{Value}";

    /// <summary>
    /// Normaliza el nombre.
    /// </summary>
    /// <returns>string | null.</returns>
    public string? ToNormalize() => Value.ToNormalize();

    /// <inheritdoc/>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <summary>
    /// Valida el nombre del inquilino: sólo números, letras y guion bajo.
    /// </summary>
    /// <param name="tenantName">Nombre del inquilino.</param>
    /// <returns>El nombre.</returns>
    private static string Validate(string? tenantName)
    {
        const string message = "Sólo se admiten números, letras y guion bajo.";

        if (tenantName is null)
        {
            throw new ArgumentNullException(nameof(tenantName), message);
        }

        return tenantName.ToIsRegexMatch(@"^[_a-zA-Z0-9]*$") ? tenantName : throw new ArgumentException(message, nameof(tenantName));
    }
}
