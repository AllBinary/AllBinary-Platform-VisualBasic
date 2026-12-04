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

    Public Class RandomTranslation

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal vector As BasicArrayList, ByVal howMuch As Integer) As BasicArrayList
        Dim myRandomFactory_ As MyRandomFactory = MyRandomFactory.getInstance()
        Dim x As Integer = -(myRandomFactory_.getNextInt(howMuch))
        Dim y As Integer = myRandomFactory_.getNextInt(howMuch)
        Dim graphicsPipe As BasicGraphicsPipeline = New BasicGraphicsPipeline(vector)
        graphicsPipe.createMatrix()
        graphicsPipe.translate(x, y)
        Return graphicsPipe.getMatrix()
        End Function
    End Class

End Namespace

