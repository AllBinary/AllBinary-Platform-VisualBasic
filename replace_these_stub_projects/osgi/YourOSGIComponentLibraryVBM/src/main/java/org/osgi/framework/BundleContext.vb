' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Interface BundleContext
        Overloads Function getBundles() As Bundle()
        Overloads Function installBundle(ByVal location As String) As Bundle
        Overloads Function registerService(ByVal clazz As String, ByVal service As Object, ByVal properties As Dictionary) As ServiceRegistration
        Overloads Function getService(ByVal reference As ServiceReference) As Object
        Overloads Function getServiceReferences(ByVal clazz As String, ByVal filter As String) As ServiceReference()
        Overloads Function getServiceReference(ByVal clazz As String) As ServiceReference
    End Interface

End Namespace

