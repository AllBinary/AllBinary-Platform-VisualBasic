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

    Public Class ArtificialIntelligence
        Implements ArtificialIntelligenceInterface
        Public Const f_AI_ID As Integer = 2
        Public Shared f_instance As ArtificialIntelligence

        Shared Sub New()
            ArtificialIntelligence.f_instance = New ArtificialIntelligence()
        End Sub
    

        Public Shared Overloads Function getInstance() As ArtificialIntelligence
        Return ArtificialIntelligence.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub processAI(ByVal layerManager_ As AllBinaryLayerManager)
        End Sub
    

        Public Overridable Overloads Function getId() As Integer
        Return 1
        End Function

        Private Sub jimpl_ArtificialIntelligenceInterface_processAI_1(ByVal jp0 As AllBinaryLayerManager) Implements ArtificialIntelligenceInterface.processAI
            Me.processAI(jp0)
        End Sub

        Private Function jimpl_IdentifierInterface_getId_1() As Integer Implements IdentifierInterface.getId
            Return Me.getId()
        End Function
    End Class

End Namespace

