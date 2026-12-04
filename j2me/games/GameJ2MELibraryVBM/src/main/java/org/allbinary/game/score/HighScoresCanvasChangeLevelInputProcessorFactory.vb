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

    Public Class HighScoresCanvasChangeLevelInputProcessorFactory
        Implements HighScoresCanvasInputProcessorFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal highScoresCanvas_ As HighScoresCanvas) As HighScoresCanvasInputProcessor
        Return New HighScoresCanvasLevelChangeInputProcessor(highScoresCanvas_)
        End Function

        Private Function jimpl_HighScoresCanvasInputProcessorFactoryInterface_getInstance_1(ByVal jp0 As HighScoresCanvas) As HighScoresCanvasInputProcessor Implements HighScoresCanvasInputProcessorFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

