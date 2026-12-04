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

    Public Class ArrayAI
        Inherits BasicAI
        Public f_artificialIntelligenceInterfaceArray As ArtificialIntelligenceInterface()
    

        Public Sub New(ByVal artificialIntelligenceInterface_ As ArtificialIntelligenceInterface(), ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        Me.f_artificialIntelligenceInterfaceArray = artificialIntelligenceInterface_
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim size As Integer = Me.f_artificialIntelligenceInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_artificialIntelligenceInterfaceArray(index).processAI(allBinaryLayerManager_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getArtificialIntelligenceInterface() As ArtificialIntelligenceInterface()
        Return Me.f_artificialIntelligenceInterfaceArray
        End Function
    End Class

End Namespace

