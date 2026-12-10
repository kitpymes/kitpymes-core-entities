// -----------------------------------------------------------------------
// <copyright file="IStoredValueObject.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Entities.ValueObjects;

/// <summary>
/// Objeto de valor de una sola columna que se puede reconstruir tal como se guardó, sin validar.
/// </summary>
/// <remarks>
/// <para>Es para la capa de datos: leer de la base un valor que ya se validó al crearlo. Las reglas pueden cambiar entre
/// versiones, y un valor guardado con una regla anterior no debe impedir leer la fila.</para>
/// <para><c>FromStored</c> está implementado de forma explícita: no se puede llamar como <c>Email.FromStored(...)</c>, sólo a
/// través de un genérico restringido a esta interfaz (por ejemplo, en el <c>HasConversion</c> de EF Core).
/// <c>Subdomain.Create</c> pasa a minúsculas y <c>FromStored</c> no: devuelve el valor tal como está guardado.
/// Para crear un valor nuevo, <c>Create</c>, que valida.</para>
/// </remarks>
/// <typeparam name="TSelf">El objeto de valor.</typeparam>
/// <typeparam name="TValue">El tipo de la columna.</typeparam>
public interface IStoredValueObject<TSelf, TValue>
    where TSelf : ValueObjectBase, IStoredValueObject<TSelf, TValue>
{
    /// <summary>
    /// Obtiene el valor que se guarda en la columna.
    /// </summary>
    TValue? Value { get; }

    /// <summary>
    /// Reconstruye el objeto de valor con el valor guardado, exacto: sin validar ni normalizar, y sin lanzar.
    /// </summary>
    /// <param name="value">El valor leído de la base.</param>
    /// <returns>El objeto de valor, con <c>Value</c> igual a <paramref name="value"/>.</returns>
    static abstract TSelf FromStored(TValue? value);
}
