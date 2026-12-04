' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class SpriteSplitterUtil
        Public f_logUtil As LogUtil
        Public f_commonSeps As CommonSeps
        Public f_commonStrings As CommonStrings
        Public f_ANIMATIONS_LABELS As String()
        Public f_DIRECTIONAL_ANIMATIONS As String
        Public f_HORIZONTAL_ANIMATIONS As String
        Public f_HORIZONTAL_SPRITE As String
        Public f_ROW_NAME As String()
        Public f__ROW As String
        Public Shared f_instance As SpriteSplitterUtil

        Shared Sub New()
            SpriteSplitterUtil.f_instance = New SpriteSplitterUtil()
        End Sub

        Public Sub New()
            Me.jfields_SpriteSplitterUtil()
        End Sub

        Private Sub jfields_SpriteSplitterUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_ANIMATIONS_LABELS = New String() {"Row Total:", "Column Total:", "Column Total:", "Row Total:", "Column Total:", "Row Total:"}
            Me.f_DIRECTIONAL_ANIMATIONS = "Directional DLRU"
            Me.f_HORIZONTAL_ANIMATIONS = "Horizontal Animations"
            Me.f_HORIZONTAL_SPRITE = "Horizontal A=R=Y F=C=X"
            Me.f_ROW_NAME = New String() {"idle", "walk", "attack", "defeat"}
            Me.f__ROW = "_row"
        End Sub
    

        Public Shared Overloads Function getInstance() As SpriteSplitterUtil
        Return SpriteSplitterUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal imageProcessorInput_ As ImageProcessorInput, ByVal totalFrames As Integer, ByVal totalAnimations As Integer, ByVal widthReduction As Integer, ByVal heightReduction As Integer, ByVal increaseWidth As Integer, ByVal increaseHeight As Integer, ByVal spriteType As String, ByVal visitor As ImageProcessedVisitor)
        Dim bufferedImage As BufferedImage = Nothing
        Dim generatedBufferedImageArray As BufferedImage()() = Nothing
        Dim bufferedImageArray As BufferedImage() = imageProcessorInput_.getBufferedImageArray()
        If True Then
        Dim index As Integer = 0
        Do While index < bufferedImageArray.Length
            bufferedImage = bufferedImageArray(index)
            Me.f_logUtil.putF(spriteType, Me, Me.f_commonStrings.f_RUN)
            If JR.sameString(spriteType, Me.f_HORIZONTAL_SPRITE) Then
                Dim cellHeight As Integer = bufferedImage.getHeight() \ totalAnimations
                Dim cellWidth As Integer = bufferedImage.getWidth() \ totalFrames
                Dim columns As Integer = totalFrames
                Dim rows As Integer = totalAnimations
                generatedBufferedImageArray = JR.newArray2(Of BufferedImage)(rows, columns)
                Me.f_logUtil.putF("Processing Individual Cells columns: " & JR.str(columns) & " rows: " & JR.str(rows), Me, Me.f_commonStrings.f_RUN)
                Me.f_logUtil.putF("Processing Individual Cells cellHeight: " & JR.str(cellHeight) & " cellWidth: " & JR.str(cellWidth), Me, Me.f_commonStrings.f_RUN)
                Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
                Dim nameEnding As String = Nothing
                Dim x As Integer = 0
                Dim y As Integer = 0
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < rows
                    y = cellHeight * index2
                    If True Then
                    Dim index3 As Integer = 0
                    Do While index3 < columns
                        x = cellWidth * index3
                        generatedBufferedImageArray(index2)(index3) = bufferedImage.getSubimage(x + widthReduction, y + heightReduction, cellWidth - (widthReduction * 2), cellHeight - (heightReduction * 2))
                        If (increaseWidth <> 0) OrElse (increaseHeight <> 0) Then
                            generatedBufferedImageArray(index2)(index3) = imageUtil_.createBufferedImageAllowTranslate(generatedBufferedImageArray(index2)(index3), cellWidth + increaseWidth, cellHeight + increaseHeight, False, True)
                        End If
                        nameEnding = JR.toString(New StringMaker().appendint(index2).append(Me.f_commonSeps.f_UNDERSCORE).appendint(index3))
                        visitor.visit(generatedBufferedImageArray(index2)(index3), nameEnding, index)
                    jcontinue7:
                        index3 += 1
                    Loop
                    End If
                    jbreak7:
                jcontinue6:
                    index2 += 1
                Loop
                End If
                jbreak6:
                Me.f_logUtil.putF("Processing Rows from Cells", Me, Me.f_commonStrings.f_RUN)
                Dim imageUnifierProperties_ As ImageUnifierProperties = New ImageUnifierProperties()
                imageUnifierProperties_.setRows(JInteger.valueOf(1))
                imageUnifierProperties_.setColumns(JInteger.valueOf(columns))
                Dim imageUnifierCell_ As ImageUnifierCell = New ImageUnifierCell(JInteger.valueOf(cellWidth - (2 * widthReduction)), JInteger.valueOf(cellHeight - (2 * heightReduction)))
                imageUnifierProperties_.setImageUnifierCell(imageUnifierCell_)
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < rows
                    y = cellHeight * index2
                    Dim tempBufferedImageArray As BufferedImage() = New BufferedImage((columns) - 1) {}
                    If True Then
                    Dim index3 As Integer = 0
                    Do While index3 < columns
                        tempBufferedImageArray(index3) = generatedBufferedImageArray(index2)(index3)
                        nameEnding = JR.toString(New StringMaker().appendint(index2).append(Me.f_commonSeps.f_UNDERSCORE).appendint(1).append(Me.f__ROW))
                    jcontinue9:
                        index3 += 1
                    Loop
                    End If
                    jbreak9:
                    Dim generatedBufferedImage As BufferedImage = ImageUnifierUtil.getInstance().getImage(tempBufferedImageArray, imageUnifierProperties_)
                    visitor.visit(generatedBufferedImage, nameEnding, index)
                jcontinue8:
                    index2 += 1
                Loop
                End If
                jbreak8:
            ElseIf JR.sameString(spriteType, Me.f_HORIZONTAL_ANIMATIONS) Then
            ElseIf JR.sameString(spriteType, Me.f_DIRECTIONAL_ANIMATIONS) Then
                Dim totalFrames2 As Integer = 4
                Dim cellHeight As Integer = bufferedImage.getHeight() \ totalFrames2
                Dim cellWidth As Integer = bufferedImage.getWidth() \ totalAnimations
                Dim columns As Integer = totalAnimations
                Dim rows As Integer = totalFrames2
                generatedBufferedImageArray = JR.newArray2(Of BufferedImage)(rows, columns)
                Me.f_logUtil.putF("Processing Individual Cells for each Direction", Me, Me.f_commonStrings.f_RUN)
                Dim nameEnding As String = Nothing
                Dim x As Integer = 0
                Dim y As Integer = 0
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < rows
                    y = cellHeight * index2
                    If True Then
                    Dim index3 As Integer = 0
                    Do While index3 < columns
                        x = cellWidth * index3
                        generatedBufferedImageArray(index2)(index3) = bufferedImage.getSubimage(x + widthReduction, y + heightReduction, cellWidth - (widthReduction * 2), cellHeight - (heightReduction * 2))
                        If (increaseWidth <> 0) OrElse (increaseHeight <> 0) Then
                            generatedBufferedImageArray(index2)(index3) = ImageUtil.getInstance().createBufferedImageAllowTranslate(generatedBufferedImageArray(index2)(index3), cellWidth + increaseWidth, cellHeight + increaseHeight, False, True)
                        End If
                        nameEnding = JR.toString(New StringMaker().append(Me.f_commonStrings.f_DIRECTION_NAME(index2)).append(Me.f_commonSeps.f_UNDERSCORE).appendint(index3))
                        visitor.visit(generatedBufferedImageArray(index2)(index3), nameEnding, index)
                    jcontinue3:
                        index3 += 1
                    Loop
                    End If
                    jbreak3:
                jcontinue2:
                    index2 += 1
                Loop
                End If
                jbreak2:
                Dim imageUnifierProperties_ As ImageUnifierProperties = New ImageUnifierProperties()
                imageUnifierProperties_.setRows(JInteger.valueOf(1))
                imageUnifierProperties_.setColumns(JInteger.valueOf(columns))
                Dim imageUnifierCell_ As ImageUnifierCell = New ImageUnifierCell(JInteger.valueOf(cellWidth - (2 * widthReduction)) + increaseWidth, JInteger.valueOf((cellHeight - (2 * heightReduction)) + increaseHeight))
                imageUnifierProperties_.setImageUnifierCell(imageUnifierCell_)
                Me.f_logUtil.putF("Processing Rows from Cells for each Direction", Me, Me.f_commonStrings.f_RUN)
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < rows
                    y = cellHeight * index2
                    Dim tempBufferedImageArray As BufferedImage() = New BufferedImage((columns) - 1) {}
                    If True Then
                    Dim index3 As Integer = 0
                    Do While index3 < columns
                        tempBufferedImageArray(index3) = generatedBufferedImageArray(index2)(index3)
                        nameEnding = JR.toString(New StringMaker().append(Me.f_commonStrings.f_DIRECTION_NAME(index2)).append(Me.f_commonSeps.f_UNDERSCORE).appendint(1).append(Me.f__ROW))
                    jcontinue5:
                        index3 += 1
                    Loop
                    End If
                    jbreak5:
                    Dim generatedBufferedImage As BufferedImage = ImageUnifierUtil.getInstance().getImage(tempBufferedImageArray, imageUnifierProperties_)
                    visitor.visit(generatedBufferedImage, nameEnding, index)
                jcontinue4:
                    index2 += 1
                Loop
                End If
                jbreak4:
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

