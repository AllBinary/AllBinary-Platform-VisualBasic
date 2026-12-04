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

    Public Class BasicArrayListUtil
        Public f_NULL_ARRAY_OF_ARRAY As BasicArrayList()()
        Public f_myRandomFactory As MyRandomFactory
        Public f_immutableInstance As BasicArrayList
        Public Shared f_instance As BasicArrayListUtil

        Shared Sub New()
            BasicArrayListUtil.f_instance = New BasicArrayListUtil()
        End Sub

        Public Sub New()
            Me.jfields_BasicArrayListUtil()
        End Sub

        Private Sub jfields_BasicArrayListUtil()
            Me.f_NULL_ARRAY_OF_ARRAY = JR.newArray2(Of BasicArrayList)(0, 0)
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
            Me.f_immutableInstance = New ImmutableBasicArrayList("Immutable", 0)
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicArrayListUtil
        Return BasicArrayListUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getRandom(ByVal list As BasicArrayList) As Object
        Dim i_random As Integer = Me.getRandomIndex(list)
        Return list.f_objectArray(i_random)
        End Function
    

        Public Overridable Overloads Function getRandomIndex(ByVal list As BasicArrayList) As Integer
        Return Me.f_myRandomFactory.getAbsoluteNextInt(list.size())
        End Function
    

        Public Overridable Overloads Sub reverse(ByVal list As BasicArrayList)
        Dim lastMinusOneIndex As Integer = list.size() - 2
        Dim temp As Object = Nothing
        Dim size As Integer = lastMinusOneIndex \ 2
        Dim secondSwapIndex As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index <= size
            secondSwapIndex = lastMinusOneIndex - index
            temp = list.removeAt(index)
            list.addAt(index, list.removeAt(secondSwapIndex))
            list.addAt(secondSwapIndex + 1, temp)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function log(ByVal list As BasicArrayList) As String
        Dim S_LABEL As String = " s: "
        Dim size As Integer = list.size()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(CommonLabels.getInstance().f_TOTAL_LABEL)
        stringBuffer.appendint(size)
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            Dim usedList As BasicArrayList = CType(list.f_objectArray(index), BasicArrayList)
            stringBuffer.append(S_LABEL)
            stringBuffer.appendint(usedList.size())
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getImmutableInstance() As BasicArrayList
        Return Me.f_immutableInstance
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim commonPhoneStrings_ As CommonPhoneStrings = CommonPhoneStrings.getInstance()
        Dim list As BasicArrayList = New BasicArrayListD()
        list.add(commonPhoneStrings_.f_ONE)
        list.add(commonPhoneStrings_.f_TWO)
        list.add(commonPhoneStrings_.f_THREE)
        list.add(commonPhoneStrings_.f_FOUR)
        list.add(commonPhoneStrings_.f_FIVE)
        list.add(commonPhoneStrings_.f_SIX)
        list.add(commonPhoneStrings_.f_SEVEN)
        list.add(commonPhoneStrings_.f_EIGHT)
        list.add(commonPhoneStrings_.f_NINE)
        BasicArrayListUtil.getInstance().reverse(list)
        JSystem.f_out.println(JR.toString(list))
        End Sub
    End Class

End Namespace

