' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class InterfaceCastProxy
        Implements InvocationHandler
        Public f_anyType As Object
    

        Public Sub New(ByVal anyType As Object)
        Me.f_anyType = anyType
        End Sub
    

        Public Shared Overloads Function newInstance(ByVal anyType As Object) As Object
        Return Proxy.newProxyInstance(ClassLoader.getSystemClassLoader(), JR.getClass(anyType).getInterfaces(), New InterfaceCastProxy(anyType))
        End Function
    

        Public Overridable Overloads Function invoke(ByVal proxyObject As Object, ByVal proxyMethod As Method, ByVal proxyArgs As Object()) As Object
        Dim methodName As String = proxyMethod.getName()
        Dim realMethod As Method = JR.getClass(Me.f_anyType).getMethod(methodName, proxyMethod.getParameterTypes())
        If Not (realMethod.isAccessible()) Then
        realMethod.setAccessible(True)
        End If
        Return proxyMethod.invoke(Me.f_anyType, proxyArgs)
        End Function
    End Class

End Namespace

