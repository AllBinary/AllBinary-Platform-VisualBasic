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

    Public Class AllAnalogControllerVisitor
        Inherits AnalogControllerVisitor

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal analogLocationInputProcessor_ As AnalogLocationInputProcessor)
        Dim analogLocationInputList As BasicArrayList = AnalogLocationInputFactory.getInstance().getList()
        Dim analogLocationInput_ As AnalogLocationInput = Nothing
        If True Then
        Dim index As Integer = analogLocationInputList.size() - 1
        Do While index >= 0
            analogLocationInput_ = CType(analogLocationInputList.[get](index), AnalogLocationInput)
            analogLocationInputProcessor_.process(allbinaryLayerManager_, analogLocationInput_)
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

