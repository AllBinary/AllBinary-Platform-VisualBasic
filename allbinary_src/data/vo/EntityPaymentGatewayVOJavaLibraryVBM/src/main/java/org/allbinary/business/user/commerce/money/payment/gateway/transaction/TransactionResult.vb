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

    Public Class TransactionResult
        Implements TransactionResultInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_keyValuePairs As HashMap
        Public f_result As String

        Private Sub jfields_TransactionResult()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal result As String)
            Me.jfields_TransactionResult()
        Try
            Me.f_result = result
            Dim tokenizer_ As Tokenizer = New Tokenizer(CommonSeps.getInstance().f_AMPERSAND)
            Dim tokens As BasicArrayList = tokenizer_.getTokensFromString(result, New BasicArrayListD())
            Dim tokenizer2 As Tokenizer = New Tokenizer(CommonSeps.getInstance().f_EQUALS)
            Dim hashtable_ As ABHashtable = tokenizer2.getTokens(tokens)
            Me.f_keyValuePairs.putAll(hashtable_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim exceptionMessage As String = "TransactionResult Constructor Failed"
            Me.f_logUtil.putF(exceptionMessage, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Sub New(ByVal keyValuePairs As HashMap)
            Me.jfields_TransactionResult()
        keyValuePairs = keyValuePairs
        Me.f_result = "Needs to have the hashmap converted to string for other constructor"
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_result
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Return Me.f_keyValuePairs
        End Function
    

        Public Overloads Function getAllPossibleKeys() As BasicArrayList
        Dim paymentTransactionKeysFactory_ As PaymentTransactionKeysFactory = PaymentTransactionKeysFactory.getInstance()
        Dim verisignResponseKeys As BasicArrayList = New BasicArrayListD()
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_RESULT))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_PNREF))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_RESPMSG))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_AUTHCODE))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_AVSADDR))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_AVSZIP))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_ORIGRESULT))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_STATUS))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_FRAUDCODE))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_FRAUDMSG))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_ERRCODE))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_SCORE))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_REASON1))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_REASON2))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_REASON3))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION1))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION2))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION3))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION4))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION5))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION6))
        verisignResponseKeys.add(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION7))
        Return verisignResponseKeys
        End Function
    

        Public Overridable Overloads Function getValues() As BasicArrayList
        Dim keyVector As BasicArrayList = Me.getAllPossibleKeys()
        Dim valueVector As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = keyVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim key As String = CType(keyVector.[get](i), String)
            If Me.f_keyValuePairs.containsKey(key) Then
                valueVector.add(Me.f_keyValuePairs.[get](key))
            Else
                Dim stringUtil_ As StringUtil = StringUtil.getInstance()
                valueVector.add(stringUtil_.f_EMPTY_STRING)
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return valueVector
        End Function
    

        Public Overridable Overloads Function getPnRef() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_PNREF)), String)
        End Function
    

        Public Overridable Overloads Function getRespMsg() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_RESPMSG)), String)
        End Function
    

        Public Overridable Overloads Function getResult() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_RESULT)), String)
        End Function
    

        Public Overridable Overloads Function getScore() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_SCORE)), String)
        End Function
    

        Public Overridable Overloads Function getStatus() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_STATUS)), String)
        End Function
    

        Public Overridable Overloads Function getFraudCode() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_FRAUDCODE)), String)
        End Function
    

        Public Overridable Overloads Function getFraudMsg() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_FRAUDMSG)), String)
        End Function
    

        Public Overridable Overloads Function getOrigResult() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_ORIGRESULT)), String)
        End Function
    

        Public Overridable Overloads Function getAvsAddr() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_AVSADDR)), String)
        End Function
    

        Public Overridable Overloads Function getAvsZip() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_AVSZIP)), String)
        End Function
    

        Public Overridable Overloads Function getErrCode() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_ERRCODE)), String)
        End Function
    

        Public Overridable Overloads Function getException1() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION1)), String)
        End Function
    

        Public Overridable Overloads Function getException2() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION2)), String)
        End Function
    

        Public Overridable Overloads Function getException3() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION3)), String)
        End Function
    

        Public Overridable Overloads Function getException4() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION4)), String)
        End Function
    

        Public Overridable Overloads Function getException5() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION5)), String)
        End Function
    

        Public Overridable Overloads Function getException6() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION6)), String)
        End Function
    

        Public Overridable Overloads Function getException7() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_EXCEPTION7)), String)
        End Function
    

        Public Overridable Overloads Function getReason1() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_REASON1)), String)
        End Function
    

        Public Overridable Overloads Function getReason2() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_REASON2)), String)
        End Function
    

        Public Overridable Overloads Function getReason3() As String
        Return CType(Me.f_keyValuePairs.[get](JR.toString(PaymentTransactionKeysFactory.getInstance().f_REASON3)), String)
        End Function

        Private Function jimpl_TransactionResultInterface_getValues_1() As BasicArrayList Implements TransactionResultInterface.getValues
            Return Me.getValues()
        End Function

        Private Function jimpl_TransactionResultInterface_getResult_2() As String Implements TransactionResultInterface.getResult
            Return Me.getResult()
        End Function

        Private Function jimpl_TransactionResultInterface_getPnRef_3() As String Implements TransactionResultInterface.getPnRef
            Return Me.getPnRef()
        End Function

        Private Function jimpl_TransactionResultInterface_getRespMsg_4() As String Implements TransactionResultInterface.getRespMsg
            Return Me.getRespMsg()
        End Function

        Private Function jimpl_TransactionResultInterface_getAvsAddr_5() As String Implements TransactionResultInterface.getAvsAddr
            Return Me.getAvsAddr()
        End Function

        Private Function jimpl_TransactionResultInterface_getAvsZip_6() As String Implements TransactionResultInterface.getAvsZip
            Return Me.getAvsZip()
        End Function

        Private Function jimpl_TransactionResultInterface_getOrigResult_7() As String Implements TransactionResultInterface.getOrigResult
            Return Me.getOrigResult()
        End Function

        Private Function jimpl_TransactionResultInterface_getStatus_8() As String Implements TransactionResultInterface.getStatus
            Return Me.getStatus()
        End Function

        Private Function jimpl_TransactionResultInterface_getFraudCode_9() As String Implements TransactionResultInterface.getFraudCode
            Return Me.getFraudCode()
        End Function

        Private Function jimpl_TransactionResultInterface_getFraudMsg_10() As String Implements TransactionResultInterface.getFraudMsg
            Return Me.getFraudMsg()
        End Function

        Private Function jimpl_TransactionResultInterface_getErrCode_11() As String Implements TransactionResultInterface.getErrCode
            Return Me.getErrCode()
        End Function

        Private Function jimpl_TransactionResultInterface_getScore_12() As String Implements TransactionResultInterface.getScore
            Return Me.getScore()
        End Function

        Private Function jimpl_TransactionResultInterface_getReason1_13() As String Implements TransactionResultInterface.getReason1
            Return Me.getReason1()
        End Function

        Private Function jimpl_TransactionResultInterface_getReason2_14() As String Implements TransactionResultInterface.getReason2
            Return Me.getReason2()
        End Function

        Private Function jimpl_TransactionResultInterface_getReason3_15() As String Implements TransactionResultInterface.getReason3
            Return Me.getReason3()
        End Function

        Private Function jimpl_TransactionResultInterface_getException1_16() As String Implements TransactionResultInterface.getException1
            Return Me.getException1()
        End Function

        Private Function jimpl_TransactionResultInterface_getException2_17() As String Implements TransactionResultInterface.getException2
            Return Me.getException2()
        End Function

        Private Function jimpl_TransactionResultInterface_getException3_18() As String Implements TransactionResultInterface.getException3
            Return Me.getException3()
        End Function

        Private Function jimpl_TransactionResultInterface_getException4_19() As String Implements TransactionResultInterface.getException4
            Return Me.getException4()
        End Function

        Private Function jimpl_TransactionResultInterface_getException5_20() As String Implements TransactionResultInterface.getException5
            Return Me.getException5()
        End Function

        Private Function jimpl_TransactionResultInterface_getException6_21() As String Implements TransactionResultInterface.getException6
            Return Me.getException6()
        End Function

        Private Function jimpl_TransactionResultInterface_getException7_22() As String Implements TransactionResultInterface.getException7
            Return Me.getException7()
        End Function
    End Class

End Namespace

