' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class TsUtil
        Public Shared f_instance As TsUtil

        Shared Sub New()
            TsUtil.f_instance = New TsUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TsUtil
        Return TsUtil.f_instance
        End Function
    

        Public Overridable Overloads Function longBitsToDouble(ByVal bits As Long) As Double
        Return JDouble.longBitsToDouble(bits)
        End Function
    

        Public Overridable Overloads Function intBitsToFloat(ByVal bits As Integer) As Single
        Return JFloat.intBitsToFloat(bits)
        End Function
    

        Public Overridable Overloads Function hashCode(ByVal anyType As Object) As Integer
        Return JR.hashCode(anyType)
        End Function
    

        Public Overridable Overloads Sub waitFor(ByVal any_ As Object, ByVal timeoutMillis As Long)
        Dim anyType As Object = CObj(any_)
        JR.wait(anyType, timeoutMillis)
        End Sub
    

        Public Overridable Overloads Function compareTo(ByVal a As String, ByVal b As String) As Integer
        Return JString.compareTo(a, b)
        End Function
    End Class

End Namespace

