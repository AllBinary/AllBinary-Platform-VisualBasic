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

    Public Class VectorCenterGenerator
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_minX As Integer
        Public f_minY As Integer
        Public f_maxX As Integer
        Public f_maxY As Integer
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_width As Integer
        Public f_height As Integer

        Private Sub jfields_VectorCenterGenerator()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_minX = JInteger.f_MAX_VALUE
            Me.f_minY = JInteger.f_MAX_VALUE
            Me.f_maxX = JInteger.f_MIN_VALUE
            Me.f_maxY = JInteger.f_MIN_VALUE
            Me.f_dx = 0
            Me.f_dy = 0
        End Sub
    

        Public Sub New()
            Me.jfields_VectorCenterGenerator()
        End Sub
    

        Public Overridable Overloads Sub calculate(ByVal hashMap As HashMap)
        Dim graphicItemArray As Object() = hashMap.keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(hashMap.[get](graphicItemArray(index)), GraphicItemInterface)
            If JR.sameString(item.getName(), LinesGraphicItem.getStaticName()) Then
                Me.getInstance(item.getPointsInterface().getPoints())
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF("minX: " & JR.str(Me.f_minX) & " minY: " & JR.str(Me.f_minY) & " maxX: " & JR.str(Me.f_maxX) & " maxY: " & JR.str(Me.f_maxY), Me, Me.f_commonStrings.f_GET_INSTANCE)
        Me.setWidth(Me.f_maxX - Me.f_minX)
        Me.setHeight(Me.f_maxY - Me.f_minY)
        Dim max As Integer = Me.getWidth()
        If Me.getHeight() > max Then
            max = Me.getHeight()
        End If
        Dim middle As Integer = max \ 2
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim s As String = JR.toString(New StringMaker().append(commonLabels_.f_WIDTH_LABEL).appendint(Me.getWidth()).append(commonLabels_.f_HEIGHT_LABEL).appendint(Me.getHeight()).append(" max: ").appendint(max).append(" middle: ").appendint(middle))
        Me.f_logUtil.putF(s, Me, Me.f_commonStrings.f_GET_INSTANCE)
        Dim currentMiddleX As Integer = Me.f_minX + (Me.getWidth() \ 2)
        Dim currentMiddleY As Integer = Me.f_minY + (Me.getHeight() \ 2)
        Me.f_dx = middle - currentMiddleX
        Me.f_dy = middle - currentMiddleY
        End Sub
    

        Public Overridable Overloads Sub transform(ByVal hashMap As HashMap)
        Me.calculate(hashMap)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(" dx: ").appendint(Me.f_dx).append(" dy: ").appendint(Me.f_dy)), Me, Me.f_commonStrings.f_GET_INSTANCE)
        Dim graphicItemArray As Object() = hashMap.keySet().toArray()
        Dim size As Integer = graphicItemArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim item As GraphicItemInterface = CType(hashMap.[get](graphicItemArray(index)), GraphicItemInterface)
            Dim list As BasicArrayList = VectorCenterGenerator.translate(item.getPointsInterface().getPoints(), Me.f_dx, Me.f_dy)
            Dim newPoints As Points = New Points()
            newPoints.addPoints(list)
            item.setPointsInterface(newPoints)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub getInstance(ByVal pointVector As BasicArrayList)
        Try
            Dim size As Integer = pointVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim point As GPoint = CType(pointVector.[get](index), GPoint)
                If point.getX() < Me.f_minX Then
                    Me.f_minX = point.getX()
                End If
                If point.getX() > Me.f_maxX Then
                    Me.f_maxX = point.getX()
                End If
                If point.getY() < Me.f_minY Then
                    Me.f_minY = point.getY()
                End If
                If point.getY() > Me.f_maxY Then
                    Me.f_maxY = point.getY()
                End If
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET_INSTANCE, e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function translate(ByVal list As BasicArrayList, ByVal x As Integer, ByVal y As Integer) As BasicArrayList
        Dim graphicsPipe As BasicGraphicsPipeline = New BasicGraphicsPipeline(list)
        graphicsPipe.createMatrix()
        graphicsPipe.translate(x, y)
        Return graphicsPipe.getMatrix()
        End Function
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    End Class

End Namespace

