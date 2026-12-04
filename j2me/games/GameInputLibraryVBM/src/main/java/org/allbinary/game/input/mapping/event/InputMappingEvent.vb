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

    Public Class InputMappingEvent
        Inherits AllBinaryEventObject
        Public f_inputToGameKeyMapping As InputToGameKeyMapping

        Private Sub jfields_InputMappingEvent()
            Me.f_inputToGameKeyMapping = InputToGameKeyMapping.getNullInstance()
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
            Me.jfields_InputMappingEvent()
        
        End Sub
    

        Public Overridable Overloads Sub setInputToGameKeyMapping(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Me.f_inputToGameKeyMapping = inputToGameKeyMapping_
        End Sub
    

        Public Overridable Overloads Function getInputToGameKeyMapping() As InputToGameKeyMapping
        Return Me.f_inputToGameKeyMapping
        End Function
    End Class

End Namespace

