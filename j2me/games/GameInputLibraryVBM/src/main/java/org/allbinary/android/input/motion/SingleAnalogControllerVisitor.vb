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

    Public Class SingleAnalogControllerVisitor
        Inherits AnalogControllerVisitor
        Public f_playerInputId As Integer
    

        Public Sub New(ByVal playerInputId As Integer)
        Me.f_playerInputId = playerInputId
        End Sub
    

        Public Overloads Overrides Sub process(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal analogLocationInputProcessor_ As AnalogLocationInputProcessor)
        Dim analogLocationInput_ As AnalogLocationInput = AnalogLocationInputFactory.getInstance().getInstanceForPlayer(Me.f_playerInputId)
        analogLocationInputProcessor_.process(allbinaryLayerManager_, analogLocationInput_)
        End Sub
    End Class

End Namespace

