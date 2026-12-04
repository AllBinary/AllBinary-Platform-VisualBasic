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

    Public Class CategoryModifierTree
        Inherits CategoryPrivateTree
        Implements CategoryModifierTreeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_directory As Directory

        Private Sub jfields_CategoryModifierTree()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_directory = Directory.getInstance()
        End Sub
    

        Public Sub New(ByVal categoryFactoryInterface_ As CategoryFactoryInterface)
            MyBase.New(categoryFactoryInterface_)
            Me.jfields_CategoryModifierTree()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "CategoryModifierTree(CategoryFactoryInterface categoryFactoryInterface)")
        End If
        End Sub
    

        Public Overridable Overloads Sub insert(ByVal parentCategoryInterface As CategoryInterface, ByVal newChildCategoryInterface As CategoryInterface)
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF("Inserting", Me, "insert()")
            End If
            If parentCategoryInterface.isValid().booleanValue() Then
                parentCategoryInterface.addChild(newChildCategoryInterface)
                Dim directoryToBeCreatedAbPath As AbPath = New AbPath(JR.str(JR.toString(newChildCategoryInterface.getRootFilePath())) & JR.str(JR.toString(newChildCategoryInterface.getPath())), StringUtil.getInstance().f_EMPTY_STRING)
                Me.f_directory.create(directoryToBeCreatedAbPath)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                    Me.f_logUtil.putF("Saving", Me, "insert()")
                End If
                Me.save(parentCategoryInterface)
                Me.save(newChildCategoryInterface)
            Else
            Throw JR.toThrow(New JException("Will Not Add Null Category"))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "insert", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal parentCategoryInterface As CategoryInterface, ByVal existingChildCategoryInterface As CategoryInterface)
        Try
            If parentCategoryInterface.isValid().booleanValue() Then
                parentCategoryInterface.addChild(existingChildCategoryInterface)
                Dim directoryToBeDeletedAbPath As AbPath = New AbPath(JR.str(JR.toString(existingChildCategoryInterface.getRootFilePath())) & JR.str(JR.toString(existingChildCategoryInterface.getPath())), StringUtil.getInstance().f_EMPTY_STRING)
                Me.delete(existingChildCategoryInterface)
                parentCategoryInterface.removeChild(existingChildCategoryInterface)
                Me.save(parentCategoryInterface)
                Me.f_directory.remove(directoryToBeDeletedAbPath)
            Else
            Throw JR.toThrow(New JException("Will Not Add Null Category"))
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_CategoryModifierTreeInterface_insert_1(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface) Implements CategoryModifierTreeInterface.insert
            Me.insert(jp0, jp1)
        End Sub

        Private Sub jimpl_CategoryModifierTreeInterface_delete_2(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface) Implements CategoryModifierTreeInterface.delete
            Me.delete(jp0, jp1)
        End Sub
    End Class

End Namespace

