' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BasicArrayList
        Public f_arrayUtil As ArrayUtil
        Public f_objectArray As Object()
        Public f_currentIndex As Integer
        Public Const f_SIZE As String = ", Size: "

        Private Sub jfields_BasicArrayList()
            Me.f_arrayUtil = ArrayUtil.getInstance()
            Me.f_currentIndex = 0
        End Sub
    

        Public Sub New(ByVal objectArray As Object())
            Me.jfields_BasicArrayList()
        Me.f_objectArray = objectArray
        End Sub
    

        Public Overridable Overloads Sub addAt(ByVal index As Integer, ByVal element As Object)
        If (index > Me.f_currentIndex) OrElse (index < 0) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(CommonLabels.getInstance().f_INDEX_LABEL)
            stringBuffer.appendint(index)
            stringBuffer.append(BasicArrayList.f_SIZE)
            stringBuffer.appendint(Me.f_currentIndex)
            Throw JR.toThrow(New JIndexOutOfBoundsException(JR.toString(stringBuffer)))
        End If
        Me.ensureCapacity(Me.f_currentIndex + 1)
        JSystem.arraycopy(Me.f_objectArray, index, Me.f_objectArray, index + 1, Me.f_currentIndex - index)
        Me.f_objectArray(index) = element
        Me.f_currentIndex += 1
        End Sub
    

        Public Overridable Overloads Function add(ByVal anyType As Object) As Boolean
        Me.ensureCapacity(Me.f_currentIndex + 1)
        Me.f_objectArray(JR.postInc(Me.f_currentIndex)) = anyType
        Return True
        End Function
    

        Public Overridable Overloads Function removeAt(ByVal index As Integer) As Object
        If index >= Me.f_currentIndex Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(CommonLabels.getInstance().f_INDEX_LABEL)
            stringBuffer.appendint(index)
            stringBuffer.append(BasicArrayList.f_SIZE)
            stringBuffer.appendint(Me.f_currentIndex)
            Throw JR.toThrow(New JIndexOutOfBoundsException(JR.toString(stringBuffer)))
        End If
        Dim oldValue As Object = Me.f_objectArray(index)
        Dim numMoved As Integer = (Me.f_currentIndex - index) - 1
        If numMoved > 0 Then
            JSystem.arraycopy(Me.f_objectArray, index + 1, Me.f_objectArray, index, numMoved)
        End If
        Me.f_objectArray(JR.preDec(Me.f_currentIndex)) = Nothing
        Return oldValue
        End Function
    

        Public Overridable Overloads Function remove(ByVal anyType As Object) As Boolean
        If anyType Is Nothing Then
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_currentIndex
                If Me.f_objectArray(index) Is Nothing Then
                    Dim numMoved As Integer = (Me.f_currentIndex - index) - 1
                    If numMoved > 0 Then
                        JSystem.arraycopy(Me.f_objectArray, index + 1, Me.f_objectArray, index, numMoved)
                    End If
                    Me.f_objectArray(JR.preDec(Me.f_currentIndex)) = Nothing
                    Return True
                End If
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        Else
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_currentIndex
                If (JR.same(anyType, Me.f_objectArray(index))) OrElse JR.equals(anyType, Me.f_objectArray(index)) Then
                    Dim numMoved As Integer = (Me.f_currentIndex - index) - 1
                    If numMoved > 0 Then
                        JSystem.arraycopy(Me.f_objectArray, index + 1, Me.f_objectArray, index, numMoved)
                    End If
                    Me.f_objectArray(JR.preDec(Me.f_currentIndex)) = Nothing
                    Return True
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function removeAll2(ByVal list As BasicArrayList) As Boolean
        Dim result As Boolean = True
        Dim size_ As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            If Me.remove(list.[get](index)) Then
            Else
                result = False
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return result
        End Function
    

        Public Overridable Overloads Function addAll2(ByVal list As BasicArrayList) As Boolean
        Me.ensureCapacity(Me.f_currentIndex + list.f_currentIndex)
        Dim listSize As Integer = list.f_currentIndex
        If True Then
        Dim index As Integer = 0
        Do While index < listSize
            Me.f_objectArray(JR.postInc(Me.f_currentIndex)) = list.f_objectArray(index)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return True
        End Function
    

        Public Overridable Overloads Function addAllList(ByVal list As BasicArrayList) As Boolean
        Dim newObjectArray As Object() = list.toArray()
        Return Me.addAll(newObjectArray)
        End Function
    

        Public Overridable Overloads Function addAll(ByVal newObjectArray As Object()) As Boolean
        Dim numSize As Integer = newObjectArray.Length
        Me.ensureCapacity(Me.f_currentIndex + numSize)
        JSystem.arraycopy(newObjectArray, 0, Me.f_objectArray, Me.f_currentIndex, numSize)
        Me.f_currentIndex = Me.f_currentIndex + numSize
        Return numSize <> 0
        End Function
    

        Public Overridable Overloads Sub ensureCapacity(ByVal minSize As Integer)
        Dim oldCapacity As Integer = Me.f_objectArray.Length
        If minSize > oldCapacity Then
            Dim newCapacity As Integer = ((oldCapacity * 3) >> 1) + 1
            If newCapacity < minSize Then
                newCapacity = minSize
            End If
            Me.f_objectArray = Me.f_arrayUtil.copyOf(Me.f_objectArray, newCapacity)
        End If
        End Sub
    

        Public Overridable Overloads Sub trimToSize()
        Dim oldCapacity As Integer = Me.f_objectArray.Length
        If Me.f_currentIndex < oldCapacity Then
            Me.f_objectArray = Me.f_arrayUtil.copyOf(Me.f_objectArray, Me.f_currentIndex)
        End If
        End Sub
    

        Public Overridable Overloads Function indexOf(ByVal anyType As Object) As Integer
        If anyType Is Nothing Then
            If True Then
            Dim i As Integer = 0
            Do While i < Me.f_currentIndex
                If Me.f_objectArray(i) Is Nothing Then
                    Return i
                End If
            jcontinue6:
                i += 1
            Loop
            End If
            jbreak6:
        Else
            If True Then
            Dim i As Integer = 0
            Do While i < Me.f_currentIndex
                If JR.equals(anyType, Me.f_objectArray(i)) Then
                    Return i
                End If
            jcontinue5:
                i += 1
            Loop
            End If
            jbreak5:
        End If
        Return -1
        End Function
    

        Public Overridable Overloads Function lastIndexOf(ByVal anyType As Object) As Integer
        If anyType Is Nothing Then
            If True Then
            Dim i As Integer = Me.f_currentIndex - 1
            Do While i >= 0
                If Me.f_objectArray(i) Is Nothing Then
                    Return i
                End If
            jcontinue8:
                i -= 1
            Loop
            End If
            jbreak8:
        Else
            If True Then
            Dim i As Integer = Me.f_currentIndex - 1
            Do While i >= 0
                If JR.equals(anyType, Me.f_objectArray(i)) Then
                    Return i
                End If
            jcontinue7:
                i -= 1
            Loop
            End If
            jbreak7:
        End If
        Return -1
        End Function
    

        Public Overridable Overloads Function [get](ByVal index As Integer) As Object
        If index >= Me.f_currentIndex Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(CommonLabels.getInstance().f_INDEX_LABEL)
            stringBuffer.appendint(index)
            stringBuffer.append(BasicArrayList.f_SIZE)
            stringBuffer.appendint(Me.f_currentIndex)
            Throw JR.toThrow(New JIndexOutOfBoundsException(JR.toString(stringBuffer)))
        End If
        Return Me.f_objectArray(index)
        End Function
    

        Public Overridable Overloads Function [set](ByVal index As Integer, ByVal element As Object) As Object
        If index >= Me.f_currentIndex Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(CommonLabels.getInstance().f_INDEX_LABEL)
            stringBuffer.appendint(index)
            stringBuffer.append(BasicArrayList.f_SIZE)
            stringBuffer.appendint(Me.f_currentIndex)
            Throw JR.toThrow(New JIndexOutOfBoundsException(JR.toString(stringBuffer)))
        End If
        Dim oldValue As Object = Me.f_objectArray(index)
        Me.f_objectArray(index) = element
        Return oldValue
        End Function
    

        Public Overridable Overloads Sub clear()
        If True Then
        Dim i As Integer = 0
        Do While i < Me.f_currentIndex
            Me.f_objectArray(i) = Nothing
        jcontinue9:
            i += 1
        Loop
        End If
        jbreak9:
        Me.f_currentIndex = 0
        End Sub
    

        Public Overridable Overloads Function size() As Integer
        Return Me.f_currentIndex
        End Function
    

        Public Overridable Overloads Function isEmpty() As Boolean
        Return Me.f_currentIndex = 0
        End Function
    

        Public Overridable Overloads Function contains(ByVal anyType As Object) As Boolean
        Return Me.indexOf(anyType) >= 0
        End Function
    

        Public Overridable Overloads Function toArray() As Object()
        Return Me.f_arrayUtil.copyOf(Me.f_objectArray, Me.f_currentIndex)
        End Function
    

        Public Overridable Overloads Function toArrayType(ByVal objectArray As Object()) As Object()
        If objectArray.Length < Me.f_currentIndex Then
            Return Me.f_arrayUtil.copyOfType(Me.f_objectArray, Me.f_currentIndex, JR.getClass(objectArray))
        End If
        JSystem.arraycopy(Me.f_objectArray, 0, objectArray, 0, Me.f_currentIndex)
        If objectArray.Length > Me.f_currentIndex Then
            objectArray(Me.f_currentIndex) = Nothing
        End If
        Return objectArray
        End Function
    

        Public Overridable Overloads Function clone() As Object
        Dim size_ As Integer = Me.size()
        Dim list As BasicArrayList = New BasicArrayListS(size_)
        Dim anyType As Object = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            anyType = Me.f_objectArray(index)
            list.add(anyType)
        jcontinue10:
            index += 1
        Loop
        End If
        jbreak10:
        Return list
        End Function
    

        Public Overrides Function ToString() As String
        Dim COMMA_SEP As String = CommonSeps.getInstance().f_COMMA_SEP
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_currentIndex
            stringBuffer.append(JR.toString(Me.f_objectArray(index)))
            stringBuffer.append(COMMA_SEP)
        jcontinue11:
            index += 1
        Loop
        End If
        jbreak11:
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

