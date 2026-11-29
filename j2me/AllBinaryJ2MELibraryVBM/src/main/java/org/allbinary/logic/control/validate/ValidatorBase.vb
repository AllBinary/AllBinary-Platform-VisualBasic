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

    Public Class ValidatorBase
        Implements ValidatorBaseInterface
        Public Shared f_instance As ValidatorBase

        Shared Sub New()
            ValidatorBase.f_instance = New ValidatorBase()
        End Sub
    

        Public Shared Overloads Function getInstance() As ValidatorBase
        Return ValidatorBase.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Return BooleanFactory.getInstance().f_TRUE
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function toHashtable() As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Function toList() As BasicArrayList
        Return BasicArrayListUtil.getInstance().getImmutableInstance()
        End Function

        Private Function jimpl_ValidatorBaseInterface_isValid_1() As Object Implements ValidatorBaseInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidatorBaseInterface_validationInfo_2() As String Implements ValidatorBaseInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_ValidatorBaseInterface_toHashtable_3() As ABHashtable Implements ValidatorBaseInterface.toHashtable
            Return Me.toHashtable()
        End Function

        Private Function jimpl_ValidatorBaseInterface_toList_4() As BasicArrayList Implements ValidatorBaseInterface.toList
            Return Me.toList()
        End Function
    End Class

End Namespace

