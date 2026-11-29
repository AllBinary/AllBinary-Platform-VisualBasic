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

    Public Class TransformInfoObjectConfigGenerator
        Implements TransformInfoObjectConfigGeneratorInterface
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigGenerator()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigGenerator()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Function process(ByVal input As String) As String
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_TransformInfoObjectConfigGeneratorInterface_process_1(ByVal jp0 As String) As String Implements TransformInfoObjectConfigGeneratorInterface.process
            Return Me.process(jp0)
        End Function
    End Class

End Namespace

