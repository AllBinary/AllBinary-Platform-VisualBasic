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

    Public Class SVGAsJSONSimpleLoader
        Public f_graphicsStrings As GraphicsStrings
        Public f_shapeTypeFactory As ShapeTypeFactory
        Public f_KEY_SVG As String
        Public f_KEY_X1 As String
        Public f_KEY_Y1 As String
        Public f_KEY_X2 As String
        Public f_KEY_Y2 As String
        Public f_KEY_CX As String
        Public f_KEY_CY As String
        Public f_KEY_R As String
        Public f_KEY_X As String
        Public f_KEY_Y As String
        Public f_ERROR_PARSE_SVG_JSON As String
        Public f_ERROR_MISSING_KEY_PREFIX As String
        Public f_ERROR_INVALID_NUMBER_PREFIX As String
        Public f_ERROR_EXPECTED_OBJECT_PREFIX As String
        Public f_EMPTY_POINTS As Integer()()
        Public f_SHAPE_SEPARATOR As Integer()
        Public f_CIRCLE_SEGMENTS As Integer
        Public Shared f_instance As SVGAsJSONSimpleLoader

        Shared Sub New()
            SVGAsJSONSimpleLoader.f_instance = New SVGAsJSONSimpleLoader()
        End Sub

        Public Sub New()
            Me.jfields_SVGAsJSONSimpleLoader()
        End Sub

        Private Sub jfields_SVGAsJSONSimpleLoader()
            Me.f_graphicsStrings = GraphicsStrings.getInstance()
            Me.f_shapeTypeFactory = ShapeTypeFactory.getInstance()
            Me.f_KEY_SVG = "svg"
            Me.f_KEY_X1 = "x1"
            Me.f_KEY_Y1 = "y1"
            Me.f_KEY_X2 = "x2"
            Me.f_KEY_Y2 = "y2"
            Me.f_KEY_CX = "cx"
            Me.f_KEY_CY = "cy"
            Me.f_KEY_R = "r"
            Me.f_KEY_X = PositionStrings.getInstance().f_X
            Me.f_KEY_Y = PositionStrings.getInstance().f_Y
            Me.f_ERROR_PARSE_SVG_JSON = "Unable to parse SVG JSON"
            Me.f_ERROR_MISSING_KEY_PREFIX = "Missing key: "
            Me.f_ERROR_INVALID_NUMBER_PREFIX = "Invalid number for key: "
            Me.f_ERROR_EXPECTED_OBJECT_PREFIX = "Expected object for: "
            Me.f_EMPTY_POINTS = PrimitiveIntUtil.getTwoDimensionalArrayInstance()
            Me.f_SHAPE_SEPARATOR = New Integer() {1000, 1000}
            Me.f_CIRCLE_SEGMENTS = 16
        End Sub
    

        Public Shared Overloads Function getInstance() As SVGAsJSONSimpleLoader
        Return SVGAsJSONSimpleLoader.f_instance
        End Function
    

        Public Overridable Overloads Function load(ByVal svgAsJson As String) As Integer()()
        If svgAsJson Is Nothing Then
            Return Me.f_EMPTY_POINTS
        End If
        Try
            Dim root As JSONObject = New JSONObject(svgAsJson)
            Dim svgValue As Object = root.opt(Me.f_KEY_SVG)
            Dim svg As JSONObject = If(svgValue Is Nothing, root, Me.asObject(svgValue, Me.f_KEY_SVG))
            Dim pointVector As BasicArrayList = New BasicArrayListD()
            Dim objectArray As Object() = svg.keysAsArray()
            Dim size As Integer = objectArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim key As String = CType(objectArray(index), String)
                Dim value As Object = svg.opt(key)
                If JString.equals(Me.f_shapeTypeFactory.f_KEY_LINE, key) Then
                    Me.addShapes(pointVector, value, Me.f_shapeTypeFactory.f_LINE)
                ElseIf JR.equals(Me.f_shapeTypeFactory, key) Then
                    Me.addShapes(pointVector, value, Me.f_shapeTypeFactory.f_CIRCLE)
                ElseIf JString.equals(Me.f_shapeTypeFactory.f_KEY_RECT, key) OrElse JString.equals(Me.f_shapeTypeFactory.f_KEY_RECTANGLE, key) Then
                    Me.addShapes(pointVector, value, Me.f_shapeTypeFactory.f_RECTANGLE)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return Me.toPoints(pointVector)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JSONException Then
                Dim e As JSONException = jt1
            Throw JR.toThrow(New JIllegalArgumentException(Me.f_ERROR_PARSE_SVG_JSON, e))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Sub addShapes(ByVal pointVector As BasicArrayList, ByVal value As Object, ByVal shapeType_ As ShapeType)
        If TypeOf value Is JSONArray Then
            Dim array As JSONArray = CType(value, JSONArray)
            Dim size As Integer = array.length()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Me.addShape(pointVector, array.opt(index), shapeType_)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Else
            Me.addShape(pointVector, value, shapeType_)
        End If
        End Sub
    

        Public Overloads Sub addShape(ByVal pointVector As BasicArrayList, ByVal value As Object, ByVal shapeType_ As ShapeType)
        Dim shape As JSONObject = Me.asObject(value, shapeType_.getName())
        If JR.same(shapeType_, Me.f_shapeTypeFactory.f_LINE) Then
            Me.addLine(pointVector, shape)
        ElseIf JR.same(shapeType_, Me.f_shapeTypeFactory.f_CIRCLE) Then
            Me.addCircle(pointVector, shape)
        Else
            Me.addRectangle(pointVector, shape)
        End If
        End Sub
    

        Public Overloads Sub addLine(ByVal pointVector As BasicArrayList, ByVal line As JSONObject)
        Me.addPoint(pointVector, Me.readInt(line, Me.f_KEY_X1), Me.readInt(line, Me.f_KEY_Y1))
        Me.addPoint(pointVector, Me.readInt(line, Me.f_KEY_X2), Me.readInt(line, Me.f_KEY_Y2))
        Me.addSeparator(pointVector)
        End Sub
    

        Public Overloads Sub addCircle(ByVal pointVector As BasicArrayList, ByVal circle As JSONObject)
        Dim cx As Integer = Me.readInt(circle, Me.f_KEY_CX)
        Dim cy As Integer = Me.readInt(circle, Me.f_KEY_CY)
        Dim radius As Integer = Me.readInt(circle, Me.f_KEY_R)
        If True Then
        Dim index As Integer = 0
        Do While index <= Me.f_CIRCLE_SEGMENTS
            Dim angle As Double = ((JMath.f_PI * 2.0R) * index) / Me.f_CIRCLE_SEGMENTS
            Dim x As Integer = CInt(JMath.round(cx + (JMath.cos(angle) * radius)))
            Dim y As Integer = CInt(JMath.round(cy + (JMath.sin(angle) * radius)))
            Me.addPoint(pointVector, x, y)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Me.addSeparator(pointVector)
        End Sub
    

        Public Overloads Sub addRectangle(ByVal pointVector As BasicArrayList, ByVal rectangle As JSONObject)
        Dim x As Integer = Me.readInt(rectangle, Me.f_KEY_X, 0)
        Dim y As Integer = Me.readInt(rectangle, Me.f_KEY_Y, 0)
        Dim width As Integer = Me.readInt(rectangle, Me.f_graphicsStrings.f_WIDTH)
        Dim height As Integer = Me.readInt(rectangle, Me.f_graphicsStrings.f_HEIGHT)
        Me.addPoint(pointVector, x, y)
        Me.addPoint(pointVector, x + width, y)
        Me.addPoint(pointVector, x + width, y + height)
        Me.addPoint(pointVector, x, y + height)
        Me.addPoint(pointVector, x, y)
        Me.addSeparator(pointVector)
        End Sub
    

        Public Overloads Sub addPoint(ByVal pointVector As BasicArrayList, ByVal x As Integer, ByVal y As Integer)
        pointVector.add(New Integer() {x, y})
        End Sub
    

        Public Overloads Sub addSeparator(ByVal pointVector As BasicArrayList)
        pointVector.add(New Integer() {Me.f_SHAPE_SEPARATOR(0), Me.f_SHAPE_SEPARATOR(1)})
        End Sub
    

        Public Overloads Function readInt(ByVal anyType As JSONObject, ByVal key As String) As Integer
        Dim value As Object = anyType.[get](key)
        If value Is Nothing Then
            Throw JR.toThrow(New JIllegalArgumentException(JR.str(Me.f_ERROR_MISSING_KEY_PREFIX) & JR.str(key)))
        End If
        Return Me.toInt(value, key)
        End Function
    

        Public Overloads Function readInt(ByVal anyType As JSONObject, ByVal key As String, ByVal defaultValue As Integer) As Integer
        Try
            If anyType.has(key) Then
                Dim value As Object = anyType.[get](key)
                Return Me.toInt(value, key)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            e.printStackTrace()
            Else
                Throw
            End If
        End Try
        Return defaultValue
        End Function
    

        Public Overloads Function toInt(ByVal value As Object, ByVal key As String) As Integer
        If TypeOf value Is Object Then
            Return CInt(JMath.round(JR.doubleValue((CObj(value)))))
        End If
        If TypeOf value Is String Then
            Return CInt(JMath.round(JDouble.parseDouble(CType(value, String))))
        End If
        Throw JR.toThrow(New JIllegalArgumentException(JR.str(Me.f_ERROR_INVALID_NUMBER_PREFIX) & JR.str(key)))
        End Function
    

        Public Overloads Function asObject(ByVal value As Object, ByVal name As String) As JSONObject
        If TypeOf value Is JSONObject Then
            Return CType(value, JSONObject)
        End If
        Throw JR.toThrow(New JIllegalArgumentException(JR.str(Me.f_ERROR_EXPECTED_OBJECT_PREFIX) & JR.str(name)))
        End Function
    

        Public Overloads Function toPoints(ByVal pointVector As BasicArrayList) As Integer()()
        If pointVector.size() = 0 Then
            Return Me.f_EMPTY_POINTS
        End If
        Dim points As Integer()() = JR.newArray2(Of Integer)(pointVector.size(), 2)
        If True Then
        Dim index As Integer = 0
        Do While index < pointVector.size()
            Dim point As Integer() = CType(pointVector.[get](index), Integer())
            points(index) = point
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return points
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim svgAsJson As String = JR.str(("{" & """" & "svg" & """" & ": {" & ChrW(10) & "")) & JR.str(("    " & """" & "rect" & """" & ": {" & ChrW(10) & "")) & JR.str(("        " & """" & "width" & """" & ": 20," & ChrW(10) & "")) & JR.str(("        " & """" & "fill" & """" & ": " & """" & "#008c00" & """" & "," & ChrW(10) & "")) & JR.str(("        " & """" & "height" & """" & ": 20" & ChrW(10) & "")) & JR.str(("    }," & ChrW(10) & "")) & JR.str(("    " & """" & "xmlns" & """" & ": " & """" & "http://www.w3.org/2000/svg" & """" & "," & ChrW(10) & "")) & JR.str(("    " & """" & "width" & """" & ": 20," & ChrW(10) & "")) & JR.str(("    " & """" & "height" & """" & ": 20" & ChrW(10) & "")) & JR.str(("}}" & ChrW(10) & ""))
        Dim points As Integer()() = SVGAsJSONSimpleLoader.getInstance().load(svgAsJson)
        Dim stringBuilder As StringMaker = New StringMaker()
        Dim size As Integer = points.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim size2 As Integer = points(index).Length
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                stringBuilder.appendint(CInt(points(index)(index2)))
                stringBuilder.append(CommonSeps.getInstance().f_COMMA)
            jcontinue6:
                index2 += 1
            Loop
            End If
            jbreak6:
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        JSystem.f_out.println(JR.toString(stringBuilder))
        End Sub
    End Class

End Namespace

