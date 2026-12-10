// -----------------------------------------------------------------------
// <copyright file="Subdomain.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Entities.ValueObjects;

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Kitpymes.Core.Entities.Internal;

/// <summary>
/// Objeto de valor para subdominios.
/// </summary>
public sealed class Subdomain : ValueObjectBase, IStoredValueObject<Subdomain, string>
{
    private Subdomain() { }

    private Subdomain(string? subdomain) => Change(subdomain);

    /// <summary>
    /// Obtiene un subdominio vacio.
    /// </summary>
    public static Subdomain Null => new ();

    /// <summary>
    /// Obtiene un valor que indica si el subdominio esta vacio.
    /// </summary>
    public bool IsNull => Value.ToIsNullOrEmpty();

    /// <summary>
    /// Obtiene el subdominio.
    /// </summary>
    public string? Value { get; private set; }

    /// <summary>
    /// Crea un nuevo nombre.
    /// </summary>
    /// <param name="subdomain">Subdominio nuevo.</param>
    /// <returns>Subdomain | ArgumentException.</returns>
    [return: NotNull]
    public static Subdomain Create(string? subdomain) => new (subdomain.ToThrowIfNotSubdomain().ToLower());

    /// <summary>
    /// Reconstruye el valor guardado tal cual, sin validar (ver <see cref="IStoredValueObject{TSelf, TValue}"/>).
    /// </summary>
    /// <param name="value">El valor leído de la base.</param>
    /// <returns>Subdomain.</returns>
    static Subdomain IStoredValueObject<Subdomain, string>.FromStored(string? value) => new () { Value = value };

    /// <summary>
    /// Modifica un subdominio.
    /// </summary>
    /// <param name="subdomain">Subdominio nuevo.</param>
    public void Change(string? subdomain) => Value = subdomain.ToThrowIfNotSubdomain();

    /// <summary>
    /// Devuelve el subdomain.
    /// </summary>
    /// <returns>string.</returns>
    public override string ToString() => $"{Value}";

    /// <inheritdoc/>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
