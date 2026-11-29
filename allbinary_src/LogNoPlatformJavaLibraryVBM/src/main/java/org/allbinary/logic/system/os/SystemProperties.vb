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

    Public Class SystemProperties
        Public Shared f_instance As SystemProperties

        Shared Sub New()
            SystemProperties.f_instance = New SystemProperties()
        End Sub
    

        Public Shared Overloads Function getInstance() As SystemProperties
        Return SystemProperties.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getArch() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getUserHomePath() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

